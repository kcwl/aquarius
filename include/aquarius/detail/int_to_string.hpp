#pragma once
#include <array>
#include <string_view>

namespace aquarius
{
	namespace detail
	{
		template <char... args>
		struct to_string
		{
			static constexpr std::array<char, sizeof...(args)> value = { args... };

			constexpr operator std::string_view() const
			{
				return std::string_view(value.data(), value.size());
			}
		};

		template <std::size_t N, char... args>
		constexpr auto int_to_string() -> std::string_view
		{
			if constexpr (N < 10)
			{
				return to_string<N + '0', args...>();
			}
			else
			{
				return int_to_string<N / 10, N % 10 + '0', args...>();
			}
		}



		template<const std::string_view& Value>
		constexpr std::size_t string_to_int()
		{
			std::size_t result = 0;
			auto f = [&]<std::size_t... I>(std::index_sequence<I...>)
			{
				((result += (Value[I] - '0') * std::pow(10, Value.size() - I - 1)), ...);
			};

			f(std::make_index_sequence<Value.size()>());

			return result;
		}
	} // namespace detail
} // namespace aquarius