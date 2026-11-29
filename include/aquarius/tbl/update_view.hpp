#pragma once
#include <aquarius/detail/struct_name.hpp>
#include <aquarius/tbl/add_string.hpp>
#include <boost/pfr.hpp>
#include <sstream>

template <auto Ptr>
class grep_view;

namespace aquarius
{
	class update_view
	{
	public:
		update_view()
			: complete_sql_()
			, has_condition_(false)
		{}

	public:
		template <typename T,typename... Args>
		update_view& operator()(T&& value, Args&&... args)
		{
			complete_sql_.str("");
			has_condition_ = false;

			using type = std::remove_cvref_t<T>;

			constexpr auto struct_name = detail::struct_name<type>();

			complete_sql_ << "update " << struct_name;

			bool start = true;

			constexpr static auto size = boost::pfr::tuple_size_v<type>;

			auto f = [&]<std::size_t... I>(std::index_sequence<I...>)
			{
				((complete_sql_ << get_fields(boost::pfr::get<I,type>(value), boost::pfr::get_name<I, type>(), start, std::forward<Args>(args)...)),
					...);
			};

			f(std::make_index_sequence<size>());

			return *this;
		}

		operator std::string() const
		{
			return complete_sql_.str();
		}

	private:
		template <auto Ptr>
		friend update_view& operator|(update_view& up, const grep_view<Ptr>& g);

		template <auto Ptr>
		void merge(const grep_view<Ptr>& g)
		{
			if (!has_condition_)
			{
				complete_sql_ << " where ";

				has_condition_ = true;
			}
			else
			{
				complete_sql_ << " and ";
			}

			complete_sql_ << static_cast<std::string>(g);
		}

		template<typename T, typename... Args>
		std::string get_fields(const T& value, std::string_view name, bool& start, Args&&... args)
		{
			std::stringstream ss{};
			auto check_adjuction = [tp = std::make_tuple(args...), name]<std::size_t... I>(std::index_sequence<I...>)
			{
				return ((name == std::get<I>(tp))&&...);
			};

			if (check_adjuction(std::make_index_sequence<sizeof...(Args)>()))
			{
				return std::string{};
			}
			else
			{
				ss << (start ? " set " : " , ") << name << " = "
					<< add_string(value);

				start = false;

				return ss.str();
			}
		}

	private:
		std::stringstream complete_sql_;

		bool has_condition_;
	};

	template <auto Ptr>
	inline update_view& operator|(update_view& up, const grep_view<Ptr>& g)
	{
		up.merge(g);
		return up;
	}

	inline static update_view update_v;
} // namespace aquarius