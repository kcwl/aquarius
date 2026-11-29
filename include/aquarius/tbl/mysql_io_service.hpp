#pragma once
#include <aquarius/detail/asio.hpp>
#include <aquarius/error_code.hpp>
#include <aquarius/tbl/mysql_type.hpp>
#include <boost/pfr.hpp>
#include <chrono>

using namespace std::chrono_literals;

namespace aquarius
{
	namespace mysql = boost::mysql;

	class mysql_io_service
	{
	public:
		explicit mysql_io_service(mysql::pool_params param)
			: param_(std::move(param))
		{}

		~mysql_io_service() = default;

	public:
		bool init()
		{
			return true;
		}

		bool enabled()
		{
			return true;
		}

		auto async_run() -> asio::awaitable<void>
		{
			pool_ptr_ =
				std::make_shared<boost::mysql::connection_pool>(co_await asio::this_coro::executor, std::move(param_));

			pool_ptr_->async_run(asio::detached);
		}

		template <typename T, typename Task>
		T visit(std::shared_ptr<Task> task)
		{
			return (*task)(this);
		}

		template <typename T, typename Task>
		auto async_visit(std::shared_ptr<Task> task) -> asio::awaitable<T>
		{
			co_return co_await (*task)(this);
		}

		void stop()
		{
			return;
		}

		auto async_stop() -> asio::awaitable<void>
		{
			co_return;
		}

		void wait(std::chrono::milliseconds)
		{
			return;
		}

		auto async_wait(std::chrono::milliseconds) -> asio::awaitable<void>
		{
			co_return;
		}

		template <typename T>
		auto async_query(std::string_view sql, error_code& ec) -> asio::awaitable<std::vector<T>>
		{
			auto conn_ptr = co_await pool_ptr_->async_get_connection(
				asio::cancel_after(1s, asio::redirect_error(asio::use_awaitable, ec)));

			std::vector<T> results{};

			if (ec)
			{
				co_return results;
			}

			boost::mysql::results result{};

			co_await conn_ptr->async_execute(sql, result,
											 asio::cancel_after(1s, asio::redirect_error(asio::use_awaitable, ec)));

			if (!ec)
			{
				for (const auto r : result.rows())
				{
					make_result<T>(results, r);
				}
			}

			co_return results;
		}

		auto async_query_only(std::string_view sql, error_code& ec) -> asio::awaitable<std::vector<std::string>>
		{
			auto conn_ptr = co_await pool_ptr_->async_get_connection(
				asio::cancel_after(1s, asio::redirect_error(asio::use_awaitable, ec)));

			std::vector<std::string> results{};

			if (ec)
			{
				co_return results;
			}

			boost::mysql::results result{};

			co_await conn_ptr->async_execute(sql, result,
											 asio::cancel_after(1s, asio::redirect_error(asio::use_awaitable, ec)));

			if (!ec)
			{
				for (const auto r : result.rows())
				{
					make_bytes_result(results, r);
				}
			}

			co_return results;
		}

		auto async_execute(std::string_view sql, error_code& ec) -> asio::awaitable<std::pair<std::size_t, int64_t>>
		{
			auto conn_ptr = co_await pool_ptr_->async_get_connection(
				asio::cancel_after(1s, asio::redirect_error(asio::use_awaitable, ec)));

			std::size_t affected{};

			int64_t last_insert_id{};

			if (!ec)
			{
				boost::mysql::results result{};

				co_await conn_ptr->async_execute(sql, result, asio::redirect_error(asio::use_awaitable, ec));

				if (!ec)
				{
					affected = result.affected_rows();

					last_insert_id = result.last_insert_id();
				}
			}

			co_return std::make_pair(affected, last_insert_id);
		}

		bool enable_transaction() const
		{
			return enable_transaction_;
		}

		auto begin() -> asio::awaitable<error_code>
		{
			return transation("BEGIN");
		}

		auto commit() -> asio::awaitable<error_code>
		{
			return transation("COMMIT");
		}

		auto rollback() -> asio::awaitable<error_code>
		{
			return transation("ROLLBACK");
		}

	private:
		auto transation(const std::string& option) -> asio::awaitable<error_code>
		{
			boost::mysql::results empty_result{};

			error_code ec{};

			boost::mysql::pooled_connection conn_ptr = co_await pool_ptr_->async_get_connection(
				asio::cancel_after(1s, asio::redirect_error(asio::use_awaitable, ec)));

			if (ec)
			{
				co_return ec;
			}

			co_await conn_ptr->async_execute(option, empty_result, asio::redirect_error(asio::use_awaitable, ec));

			co_return ec;
		}

		template <typename T, typename Row>
		void make_result(std::vector<T>& results, const Row& row)
		{
			auto to_struct = [&, this]<std::size_t... I>(std::index_sequence<I...>)
			{ return T{ cast<boost::pfr::tuple_element_t<I, T>>(row[I])... }; };

			constexpr static auto size = boost::pfr::tuple_size_v<T>;

			results.push_back(to_struct(std::make_index_sequence<size>{}));
		}

		template <typename T, typename Row>
		requires(std::is_integral_v<T>)
		void make_result(std::vector<T>& results, const Row& row)
		{
			std::stringstream ss{};

			ss << row[0];

			T result{};

			ss >> result;

			results.push_back(result);
		}

		template <typename Row>
		void make_bytes_result(std::vector<std::string>& results, const Row& row)
		{
			std::stringstream ss{};
			for (std::size_t i = 0; i < row.size(); ++i)
			{
				ss.str("");
				ss << row[i];
				results.push_back(ss.str());
			}
		}

		template <typename T, typename Field>
		auto cast(const Field& field)
		{
			std::stringstream ss{};
			ss << field;

			std::remove_cvref_t<T> value{};

			ss >> value;

			return value;
		}

	private:
		asio::any_io_executor executor_;

		boost::mysql::pool_params param_;

		std::shared_ptr<boost::mysql::connection_pool> pool_ptr_;

		bool enable_transaction_;
	};
} // namespace aquarius